class Solution {
    public boolean splitString(String s) {
        int n = s.length();
        for (int first = 1; first < n; first++) {
            // A value of sixteen or more digits can't be followed by a piece short enough to match, so such cuts are skipped.
            long value = 0;
            boolean tooBig = false;
            for (int i = 0; i < first; i++) {
                value = value * 10 + (s.charAt(i) - '0');
                if (value >= 1000000000000000L) {
                    tooBig = true;
                    break;
                }
            }
            if (tooBig || value == 0) continue;
            int pos = first;
            long want = value - 1;
            while (want >= 0) {
                int begin = pos;
                if (want == 0) {
                    if (s.substring(begin).replace("0", "").isEmpty()) return true;
                    break;
                }
                String digits = String.valueOf(want);
                int start = begin;
                while (start < n && s.charAt(start) == '0') start++;
                if (!s.startsWith(digits, start)) break;
                int end = start + digits.length();
                pos = end;
                want--;
                if (pos == n) return true;
            }
        }
        return false;
    }
}
