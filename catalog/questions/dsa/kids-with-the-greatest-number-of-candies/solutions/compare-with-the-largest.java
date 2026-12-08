class Solution {
    public List<Boolean> kidsWithCandies(int[] candies, int extraCandies) {
        int most = 0;
        for (int count : candies) {
            most = Math.max(most, count);
        }
        List<Boolean> result = new ArrayList<>();
        for (int count : candies) {
            result.add(count + extraCandies >= most);
        }
        return result;
    }
}
