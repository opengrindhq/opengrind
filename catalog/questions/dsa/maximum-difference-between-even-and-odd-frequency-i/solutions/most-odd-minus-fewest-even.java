class Solution {
    public int maxDifference(String s) {
        int[] count = new int[26];
        for (char ch : s.toCharArray()) count[ch - 'a']++;
        int mostOdd = Integer.MIN_VALUE, fewestEven = Integer.MAX_VALUE;
        for (int c : count) {
            if (c == 0) continue;
            if (c % 2 == 1) mostOdd = Math.max(mostOdd, c);
            else fewestEven = Math.min(fewestEven, c);
        }
        return mostOdd - fewestEven;
    }
}
