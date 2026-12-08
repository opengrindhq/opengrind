class Solution {
    private int toMinutes(String text) {
        String suffix = text.substring(text.length() - 2);
        String body = text.substring(0, text.length() - 2);
        int colon = body.indexOf(':');
        int hour = Integer.parseInt(colon < 0 ? body : body.substring(0, colon));
        int minute = colon < 0 ? 0 : Integer.parseInt(body.substring(colon + 1));
        return (hour % 12 + (suffix.equals("pm") ? 12 : 0)) * 60 + minute;
    }

    public String timeDifference(String first, String second) {
        int gap = Math.floorMod(toMinutes(second) - toMinutes(first), 1440);
        return String.format("%02d:%02d", gap / 60, gap % 60);
    }
}
