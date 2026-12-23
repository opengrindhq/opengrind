class UndergroundSystem:
    def __init__(self):
        self.tapped_in = {}  # rider id -> (station, time of tap-in)
        self.totals = {}  # (start, end) -> [sum of trip durations, number of trips]

    def check_in(self, id, station_name, t):
        self.tapped_in[id] = (station_name, t)

    def check_out(self, id, station_name, t):
        start, t_in = self.tapped_in.pop(id)
        duration = t - t_in
        pair = (start, station_name)
        entry = self.totals.setdefault(pair, [0, 0])
        entry[0] += duration
        entry[1] += 1

    def get_average_time(self, start_station, end_station):
        pair = (start_station, end_station)
        total, count = self.totals[pair]
        return total / count
