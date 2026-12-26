import java.util.Arrays;

class Solution {
    public int secondLargest(int[] arr) {
        int[] distinct = Arrays.stream(arr).distinct().sorted().toArray();
        return distinct.length >= 2 ? distinct[distinct.length - 2] : -1;
    }
}
