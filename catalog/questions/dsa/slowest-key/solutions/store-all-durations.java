import java.util.*;

class Solution {
    public char slowestKey(int[] releaseTimes, String keysPressed) {
        List<int[]> pairs = new ArrayList<>();
        pairs.add(new int[] {releaseTimes[0], keysPressed.charAt(0)});
        for (int i = 1; i < releaseTimes.length; i++) {
            pairs.add(new int[] {releaseTimes[i] - releaseTimes[i - 1], keysPressed.charAt(i)});
        }
        pairs.sort((a, b) -> a[0] != b[0] ? Integer.compare(b[0], a[0]) : Integer.compare(b[1], a[1]));
        return (char) pairs.get(0)[1];
    }
}
