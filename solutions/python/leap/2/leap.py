"""
Leap Year
"""

def leap_year(year):
    """
    defines leap year by year divisible by 4, but not 100, but yes 400
    """
    if year % 4 == 0:
        if year % 100 == 0:
            if year % 400 == 0:
                return True
            else:
                return False
        else:
            return True
    return False
        
                
