#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long sumDigitDifferences(vector<int>& nums) {
        long long n = nums.size();
        int width = to_string(nums[0]).size();
        long long square = n * n;  // every number set against every number, itself included
        long long total = 0;
        long long power = 1;
        for (int pos = 0; pos < width; pos++) {
            long long counts[10] = {0};
            for (int x : nums) {
                counts[(x / power) % 10]++;
            }
            long long cells[10];
            long long same = 0;
            for (int d = 0; d < 10; d++) {
                cells[d] = counts[d] * counts[d];  // numbers that share a digit agree in this many cells of the square
                same += cells[d];
            }
            long long differ = (square - same) / 2;  // the square holds each pair twice
            total += differ;
            power *= 10;
        }
        return total;
    }
};
