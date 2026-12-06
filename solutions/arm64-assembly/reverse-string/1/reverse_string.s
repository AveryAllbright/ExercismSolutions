.text
.globl reverse //makes reverse visible to outside callers

reverse: //label to a memory address, starts on the following line and executes downward, requires no declaration "fun(c[tion]), etc"
    mov x1, x0 //copy x0 into register x1

find_end:
        ldrb w2, [x1] //read byte from memory at x1 into new 32bit register w2 (view of x2)
        cbz w2, found_end //cbz == Compare and Branch if Zero, w2 == data loaded in previous line, found_end == where to branch to
        add x1, x1, #1 //else, load into x1 x1 shifted by immediate literal; ie: x1 is a byte address, so 1 advances by 1 byte.
        b find_end //b == branch (basically a goto)

found_end: 
        sub x1, x1, #1 //same as add but back shifts 1 byte instead
        mov x3, x0 //reference to the start of string

swap_loop:
        cmp x3, x1 // compares x3 to x1
        b.hs done //if x3>=x1, we've crossed the middle of the string

        ldrb w2, [x3] // temp = byte on left
        ldrb w4, [x1] // get right byte

        strb w4, [x3] // store the right byte into the left
        strb w2, [x1] // store the left byte into the right

        add x3, x3, #1 //shift x3 by one right
        sub x1, x1, #1 // shift x1 by one left
        b swap_loop //goto; ie, do a loop

done:
        ret
         