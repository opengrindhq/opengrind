class Solution {
    public String scheduleMatches(int[] occupied, int m) {
        int last = 0;
        for (int d : occupied) last = Math.max(last, d);
        boolean[] blocked = new boolean[last + 1];
        int distinct = 0;
        for (int d : occupied) {
            if (!blocked[d]) {
                blocked[d] = true;
                distinct++;
            }
        }
        if (m > last - distinct) return "No schedule";
        StringBuilder out = new StringBuilder();
        int booked = 0;
        for (int day = 1; day <= last; day++) {
            if (day > 1) out.append(' ');
            if (!blocked[day] && booked < m) {
                out.append('X');
                booked++;
            } else {
                out.append(day);
            }
        }
        return out.toString();
    }
}
