"""Lasagna"""

EXPECTED_BAKE_TIME = 40
PREPARATION_TIME = 2


def bake_time_remaining(cooked_time):
    """Calculate the time remaining for the lasagna bake"""
    return EXPECTED_BAKE_TIME - cooked_time


def preparation_time_in_minutes(layers):
    """Calculate the time taken to prepare based on the number of layers"""
    return layers * PREPARATION_TIME


def elapsed_time_in_minutes(num_layers, cooked_time):
    """Calculate the time spent working on pasta"""
    return cooked_time + preparation_time_in_minutes(num_layers)