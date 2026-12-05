def is_armstrong_number(number):
    final = number
    count = len(str(number))
    checks = []
    for index in range(count):
        temp = number % 10
        checks.append(temp)
        number = number // 10

    sum = 0
    for item in checks:
        sum += item**count
    return sum == final