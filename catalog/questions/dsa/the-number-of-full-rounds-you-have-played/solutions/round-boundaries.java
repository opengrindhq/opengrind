class Solution {
    public int numberOfRounds(String loginTime, String logoutTime) {
        int start = Integer.parseInt(loginTime.substring(0, 2)) * 60 + Integer.parseInt(loginTime.substring(3, 5));
        int end = Integer.parseInt(logoutTime.substring(0, 2)) * 60 + Integer.parseInt(logoutTime.substring(3, 5));
        if (end < start) end += 24 * 60;
        int firstStart = (start + 14) / 15 * 15;
        int lastEnd = end / 15 * 15;
        return Math.max(0, (lastEnd - firstStart) / 15);
    }
}
