class Solution {
public:
    int kItemsWithMaximumSum(int numOnes, int numZeros, int numNegOnes, int k) {
        int onesTaken = 0, zerosTaken = 0, negTaken = 0;
        int total = 0;
        for (int pick = 0; pick < k; pick++) {
            int number;
            // Pick the largest number still in the bag.
            if (onesTaken < numOnes) {
                number = 1;
                onesTaken++;
            } else if (zerosTaken < numZeros) {
                number = 0;
                zerosTaken++;
            } else {
                number = -1;
                negTaken++;
            }
            total += number;
        }
        return total;
    }
};
