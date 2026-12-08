class Solution {
    public double timeDifference(String times) {
        int dash = times.indexOf('-');
        int start = toMinutes(times.substring(0, dash));
        int end = toMinutes(times.substring(dash + 1));
        return Math.floorMod(end - start, 1440) / 60.0;
    }

    private int toMinutes(String text) {
        int colon = text.indexOf(':');
        int hour = Integer.parseInt(text.substring(0, colon)) % 12;
        int minute = Integer.parseInt(text.substring(colon + 1, colon + 3));
        if (text.charAt(text.length() - 2) == 'p') hour += 12;
        return hour * 60 + minute;
    }
}
