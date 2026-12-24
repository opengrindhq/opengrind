import java.util.*;

class Solution {
    public String nextClosestTime(String time) {
        char[] digits = {time.charAt(0), time.charAt(1), time.charAt(3), time.charAt(4)};
        int now = Integer.parseInt(time.substring(0, 2)) * 60 + Integer.parseInt(time.substring(3));
        List<String> hours = new ArrayList<>(), minutes = new ArrayList<>();
        for (char a : digits)
            for (char b : digits) {
                String pair = "" + a + b;
                if (Integer.parseInt(pair) < 24) hours.add(pair);
                if (Integer.parseInt(pair) < 60) minutes.add(pair);
            }
        int bestGap = 1441;
        String best = time;
        for (String hour : hours)
            for (String minute : minutes) {
                int t = Integer.parseInt(hour) * 60 + Integer.parseInt(minute);
                int ahead = t - now;
                int gap = ahead > 0 ? ahead : ahead + 1440;
                if (gap < bestGap) { bestGap = gap; best = hour + ":" + minute; }
            }
        return best;
    }
}
