class Solution {
    public String maximumTime(String time) {
        for (int total = 23 * 60 + 59; total >= 0; total--) {
            int hour = total / 60;
            int minute = total % 60;
            String candidate = "" + hour / 10 + hour % 10 + ":" + minute / 10 + minute % 10;
            int clash = -1; // the first place where a given digit differs
            for (int place = 0; place < 5; place++) {
                if (time.charAt(place) != '?' && time.charAt(place) != candidate.charAt(place)) {
                    clash = place;
                    break;
                }
            }
            if (clash == -1) {
                return candidate;
            }
        }
        return "";
    }
}
