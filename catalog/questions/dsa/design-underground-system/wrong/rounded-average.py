class UndergroundSystem:
    # Wrong on purpose: the average is cut down to a whole number of time units.
    def __init__(self):
        self.tapped_in = {}
        self.totals = {}

    def check_in(self, id, station_name, t):
        self.tapped_in[id] = (station_name, t)

    def check_out(self, id, station_name, t):
        start, t_in = self.tapped_in.pop(id)
        entry = self.totals.setdefault((start, station_name), [0, 0])
        entry[0] += t - t_in
        entry[1] += 1

    def get_average_time(self, start_station, end_station):
        total, count = self.totals[(start_station, end_station)]
        return float(total // count)
