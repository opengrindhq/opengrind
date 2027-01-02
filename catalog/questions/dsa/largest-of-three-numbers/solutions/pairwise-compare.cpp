class Solution {
public:
    int largestOfThree(int a, int b, int c) {
        int numbers[3] = {a, b, c};
        int best = numbers[0];
        for (int i = 1; i < 3; i++) {
            if (numbers[i] > best) best = numbers[i];
        }
        return best;
    }
};
