def is_armstrong_number(number):
    final = number
    count = len(str(number))
    checks = []
    for _ in range(count):
        temp = number % 10
        checks.append(temp)
        number = number // 10

    total = 0
    for item in checks:
        total += item**count
    return total == final