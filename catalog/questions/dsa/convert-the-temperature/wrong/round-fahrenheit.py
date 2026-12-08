def convert_temperature(celsius: float) -> list[float]:
    # Wrong on purpose: rounds the Fahrenheit value to two decimal places.
    return [celsius + 273.15, round(celsius * 1.8 + 32, 2)]
