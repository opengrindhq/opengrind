class Solution {
    public boolean makeStringsEqual(String s, String target) {
        if (s.equals(target)) return true;
        int keeper = target.indexOf('1'); // this position must end as 1, so it can hold a 1 throughout
        int giver = s.indexOf('1');
        if (keeper < 0 || giver < 0) return false;

        int n = s.length();
        char[] bits = s.toCharArray();
        for (int step = 0; step < n; step++) {
            int at = (keeper + step) % n; // the keeper first, then round the rest
            char held = bits[at];
            char wanted = target.charAt(at);
            if (held == wanted) continue;
            int i = keeper;
            int j = at == keeper ? giver : at;
            int a = bits[i] - '0', b = bits[j] - '0';
            bits[i] = (char) ('0' + (a | b));
            bits[j] = (char) ('0' + (a ^ b));
        }
        return new String(bits).equals(target);
    }
}
