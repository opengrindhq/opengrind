class UndergroundSystem:
    def __init__(self):
        self.tapped_in = {}  # rider id -> (station, time of tap-in)
        self.trips = []  # (start station, end station, duration) for every finished trip

    def check_in(self, id, station_name, t):
        self.tapped_in[id] = (station_name, t)

    def check_out(self, id, station_name, t):
        start, t_in = self.tapped_in.pop(id)
        self.trips.append((start, station_name, t - t_in))

    def get_average_time(self, start_station, end_station):
        times = [duration for start, end, duration in self.trips if start == start_station and end == end_station]
        return sum(times) / len(times)
