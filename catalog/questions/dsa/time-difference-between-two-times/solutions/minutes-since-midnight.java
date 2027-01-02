class Solution {
    public double timeDifference(String times) {
        int dash = times.indexOf('-');
        int start = toMinutes(times.substring(0, dash));
        int end = toMinutes(times.substring(dash + 1));
        int gap = end - start;
        // An end before the start is on the next day. The remainder adds that day.
        // floorMod, because % keeps a minus sign.
        int forward = Math.floorMod(gap, 1440);
        return forward / 60.0;
    }

    private int toMinutes(String text) {
        int colon = text.indexOf(':');
        // 12 begins each half of the day, so it counts as 0.
        int hour = Integer.parseInt(text.substring(0, colon)) % 12;
        int minute = Integer.parseInt(text.substring(colon + 1, colon + 3));
        if (text.charAt(text.length() - 2) == 'p') hour += 12;
        int total = hour * 60 + minute;
        return total;
    }
}
