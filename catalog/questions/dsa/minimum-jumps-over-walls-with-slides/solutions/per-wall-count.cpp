#include <vector>
using namespace std;

class Solution {
public:
    long long minJumps(vector<int>& heights, int climb, int slide) {
        long long net = climb - slide;
        long long total = 0;
        for (int h : heights) {
            if (h <= climb) {
                total += 1;
            } else {
                total += 1 + (h - climb + net - 1) / net;
            }
        }
        return total;
    }
};
