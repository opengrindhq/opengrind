class Solution {
public:
    int largestOfThree(int a, int b, int c) {
        int best = a;
        if (b > best) best = b;
        if (c > best) best = c;
        return best;
    }
};
