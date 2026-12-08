class UndergroundSystem:
    # Wrong on purpose: the first tap-in of a rider is kept for good, so later rides start from the wrong time.
    def __init__(self):
        self.tapped_in = {}
        self.totals = {}

    def check_in(self, id, station_name, t):
        self.tapped_in.setdefault(id, (station_name, t))

    def check_out(self, id, station_name, t):
        start, t_in = self.tapped_in[id]
        entry = self.totals.setdefault((start, station_name), [0, 0])
        entry[0] += t - t_in
        entry[1] += 1

    def get_average_time(self, start_station, end_station):
        total, count = self.totals[(start_station, end_station)]
        return total / count
