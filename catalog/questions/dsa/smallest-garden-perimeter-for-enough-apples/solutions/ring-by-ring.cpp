class Solution {
public:
    long long minimumPerimeter(long long neededApples) {
        long long half = 0;  // the plot's half-width: its side is 2 * half
        long long total = 0;
        while (total < neededApples) {
            half++;
            long long ring = 12 * half * half;  // four sides, each with 3 * half * half apples
            total += ring;
        }
        return 8 * half;
    }
};
