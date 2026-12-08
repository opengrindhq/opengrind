class Solution {
    public int[] distributeCandies(int candies, int numPeople) {
        int[] result = new int[numPeople];
        int gift = 1, person = 0;
        while (candies > 0) {
            // The last gift is cut short when fewer candies are left than the gift size.
            int amount = Math.min(gift, candies);
            result[person] += amount;
            candies -= amount;
            gift++;
            person = (person + 1) % numPeople;
        }
        return result;
    }
}
