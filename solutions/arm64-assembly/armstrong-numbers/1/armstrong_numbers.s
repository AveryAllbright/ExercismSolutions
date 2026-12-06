.text
.globl is_armstrong_number

is_armstrong_number:
        mov x1, x0 //copy the input to the next register to make sure we have our base to compare against
        mov x2, x0 //store a copy to manipulate as well
        mov x3, #0 //set register x3 to 0. we will call this 'count'
        mov x4, #0 //set register x4 to 0. we will call this "total"
        mov x9, #10 //sets register x9 to 10. This is our "magic number" for dividing by 10, which lets us count out places

count_digits:
        add x3, x3, #1 //increment the count
        udiv x2, x2, x9 //divide by 10s
        cbnz x2, count_digits //if we haven't hit zero, go again.

        mov x2, x1
        
digit_loop:
        udiv x5, x2, x9 //x5 = x2 / x9
        mul x6, x5, x9 // x6 = x5 * x9
        sub x7, x2, x6  //x7 = x2 - x6

        mov x11, #1 // pow tracker
        mov x8, x3 

pow_loop:
        cbz x8, pow_done // branch when x8 is 0
        mul x11, x11, x7 // pow tracker *= the digit
        sub x8, x8, #1 //count down
        b pow_loop

pow_done:
        add x4, x4, x11 // sum together parts
        mov x2, x5 //advance number 
        cbnz x2, digit_loop

        cmp x4, x1 
        cset w0, eq
        ret