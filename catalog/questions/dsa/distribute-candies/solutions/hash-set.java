import java.util.HashSet;

class Solution {
    public int distributeCandies(int[] candyType) {
        int half = candyType.length / 2; // how many candies she eats
        HashSet<Integer> types = new HashSet<>(); // each type once, however many candies have it
        for (int candy : candyType) {
            types.add(candy);
        }
        return Math.min(types.size(), half);
    }
}
