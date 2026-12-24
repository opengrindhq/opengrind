class Solution {
    public List<Boolean> kidsWithCandies(int[] candies, int extraCandies) {
        int largest = 0;
        for (int count : candies) {
            largest = Math.max(largest, count);
        }

        List<Boolean> result = new ArrayList<>();
        for (int count : candies) {
            int total = count + extraCandies;
            result.add(total >= largest);
        }
        return result;
    }
}
