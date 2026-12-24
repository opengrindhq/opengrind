import java.util.Arrays;

class Solution {
    public char findTheDifference(String s, String t) {
        char[] sortedS = s.toCharArray();
        char[] sortedT = t.toCharArray();
        Arrays.sort(sortedS);
        Arrays.sort(sortedT);
        for (int i = 0; i < sortedS.length; i++) {
            if (sortedS[i] != sortedT[i]) {
                return sortedT[i];
            }
        }
        // The sorted copies agree on every position of s, so the added letter sorts last.
        return sortedT[sortedT.length - 1];
    }
}
