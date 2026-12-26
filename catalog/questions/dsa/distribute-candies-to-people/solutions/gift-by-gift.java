class Solution {
    public int[] distributeCandies(int candies, int numPeople) {
        int[] result = new int[numPeople];
        int gift = 1, person = 0;
        while (candies > 0) {
            // The amount is the gift size, or the candies left if that is less.
            int amount = Math.min(gift, candies);
            result[person] += amount;
            candies -= amount;
            gift++;
            person = (person + 1) % numPeople;
        }
        return result;
    }
}
