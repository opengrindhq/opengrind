/** Makes each weekend day cost a percent more. */
class WeekendRule implements PriceRule {
    int percent = 0;

    @Override
    public long adjust(long total, int start, int end, long rate) {
        if (percent == 0) {
            return total;
        }
        long weekendDays = 0;
        for (int day = start; day < end; day++) {
            if (day % 7 >= 5) {
                weekendDays++;
            }
        }
        long dayPrice = rate * (100 + percent) / 100;
        return total + weekendDays * (dayPrice - rate);
    }
}
