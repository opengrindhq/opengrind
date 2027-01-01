class Solution {
    public String scheduleMatches(int[] occupied, int m) {
        int last = 0;
        for (int d : occupied) last = Math.max(last, d);
        boolean[] blocked = new boolean[last + 1];
        int free = last;
        for (int listed : occupied) {
            if (!blocked[listed]) {
                blocked[listed] = true;
                free--;
            }
        }
        if (m > free) return "No schedule";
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
