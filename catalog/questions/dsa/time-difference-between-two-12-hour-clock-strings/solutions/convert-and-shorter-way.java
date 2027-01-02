class Solution {
    private int toMinutes(String clock) {
        String suffix = clock.substring(clock.length() - 2);
        String body = clock.substring(0, clock.length() - 2);
        int colon = body.indexOf(':');
        int minute = colon < 0 ? 0 : Integer.parseInt(body.substring(colon + 1));
        int hour = Integer.parseInt(colon < 0 ? body : body.substring(0, colon)) % 12 + (suffix.equals("pm") ? 12 : 0);
        int total = hour * 60 + minute;
        return total;
    }

    public String timeDifference(String first, String second) {
        int start = toMinutes(first);
        int finish = toMinutes(second);
        int difference = finish - start;
        int gap = Math.floorMod(difference, 1440);
        int hours = gap / 60;
        int minutes = gap % 60;
        return String.format("%02d:%02d", hours, minutes);
    }
}
