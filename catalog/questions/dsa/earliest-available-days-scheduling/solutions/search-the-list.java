class Solution {
    public String scheduleMatches(int[] occupied, int m) {
        int last = 0;
        for (int d : occupied) last = Math.max(last, d);
        StringBuilder out = new StringBuilder();
        int booked = 0;
        for (int day = 1; day <= last; day++) {
            boolean blocked = false;
            for (int i = 0; i < occupied.length; i++) {
                if (occupied[i] == day) {
                    blocked = true;
                    break;
                }
            }
            if (day > 1) out.append(' ');
            if (!blocked && booked < m) {
                out.append('X');
                booked++;
            } else {
                out.append(day);
            }
        }
        if (booked < m) return "No schedule";
        return out.toString();
    }
}
