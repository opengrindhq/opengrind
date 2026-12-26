import java.util.Arrays;

class Solution {
    public String multisetCheck(String a, String b, String c) {
        char[] all = (a + b).toCharArray();
        char[] sortedC = c.toCharArray();
        Arrays.sort(all);
        Arrays.sort(sortedC);
        return Arrays.equals(all, sortedC) ? "YES" : "NO";
    }
}
