class Solution {
    public String nextClosestTime(String time) {
        char[] digits = {time.charAt(0), time.charAt(1), time.charAt(3), time.charAt(4)};
        int now = Integer.parseInt(time.substring(0, 2)) * 60 + Integer.parseInt(time.substring(3));
        int bestGap = 1441, best = now;
        for (char a : digits)
            for (char b : digits)
                for (char c : digits)
                    for (char d : digits) {
                        int hour = Integer.parseInt("" + a + b);
                        int minute = Integer.parseInt("" + c + d);
                        if (hour >= 24 || minute >= 60) continue;
                        int t = hour * 60 + minute;
                        int gap = Math.floorMod(t - now, 1440);
                        if (gap == 0) gap = 1440;
                        if (gap < bestGap) { bestGap = gap; best = t; }
                    }
        return String.format("%02d:%02d", best / 60, best % 60);
    }
}
