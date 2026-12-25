import java.util.Arrays;

class Solution {
    public int distributeCandies(int[] candyType) {
        int half = candyType.length / 2; // how many candies she eats
        int[] ordered = candyType.clone(); // a sorted copy: equal types end up side by side
        Arrays.sort(ordered);
        int types = 1; // the first candy starts the first type
        for (int i = 1; i < ordered.length; i++) {
            int before = ordered[i - 1];
            int value = ordered[i];
            if (value != before) {
                types += 1;
            }
        }
        return Math.min(types, half);
    }
}
