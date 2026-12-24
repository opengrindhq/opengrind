class Solution {
    public String nextClosestTime(String time) {
        String allowed = time.replace(":", "");
        int now = Integer.parseInt(time.substring(0, 2)) * 60 + Integer.parseInt(time.substring(3));
        for (int step = 1; step <= 1440; step++) {
            int t = (now + step) % 1440;
            String text = "" + t / 600 + t / 60 % 10 + ":" + t % 60 / 10 + t % 60 % 10;
            boolean fits = true;
            for (char ch : text.replace(":", "").toCharArray())
                if (allowed.indexOf(ch) < 0) fits = false;
            if (fits) return text;
        }
        return time;
    }
}
