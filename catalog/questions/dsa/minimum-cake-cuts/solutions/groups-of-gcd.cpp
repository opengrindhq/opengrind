class Solution {
public:
    int minCuts(int cakes, int people) {
        int a = cakes, b = people;
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return people - a;
    }
};
