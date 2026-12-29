class Solution {
public:
    int minCuts(int cakes, int people) {
        int a = cakes, b = people;
        while (b != 0) {
            int left = a % b;
            a = b;
            b = left;
        }
        return people - a; // a is the number of equal groups
    }
};
