class Solution {
public:
    int operationsToIdentity(int n) {
        int m = n - 1;
        int steps = 1;
        long long index = 2 % m;
        while (index != 1 % m) {
            index = index * 2 % m;
            steps++;
        }
        return steps;
    }
};
