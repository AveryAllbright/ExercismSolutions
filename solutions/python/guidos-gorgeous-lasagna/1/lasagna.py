EXPECTED_BAKE_TIME = 40
PREPARATION_TIME = 2


def bake_time_remaining(cookedTime):
    """Calculate the time remaining for the lasagna bake"""
    return EXPECTED_BAKE_TIME - cookedTime


def preparation_time_in_minutes(layers):
    """Calculate the time taken to prepare based on the number of layers"""
    return layers * PREPARATION_TIME


def elapsed_time_in_minutes(numLayers, cookedTime):
    """Calculate the time spent working on pasta"""
    return cookedTime + preparation_time_in_minutes(numLayers)