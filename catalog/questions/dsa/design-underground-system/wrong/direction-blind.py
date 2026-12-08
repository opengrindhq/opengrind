class UndergroundSystem:
    # Wrong on purpose: both directions of a pair share one total.
    def __init__(self):
        self.tapped_in = {}
        self.totals = {}

    def check_in(self, id, station_name, t):
        self.tapped_in[id] = (station_name, t)

    def check_out(self, id, station_name, t):
        start, t_in = self.tapped_in.pop(id)
        key = tuple(sorted((start, station_name)))
        entry = self.totals.setdefault(key, [0, 0])
        entry[0] += t - t_in
        entry[1] += 1

    def get_average_time(self, start_station, end_station):
        total, count = self.totals[tuple(sorted((start_station, end_station)))]
        return total / count
