#include <vector>
using namespace std;

class Solution {
public:
    long long countOptions(vector<int>& pants, vector<int>& shirts, vector<int>& shoes, vector<int>& skirts, int budget) {
        long long ways = 0;
        for (int p : pants)
            for (int s : shirts)
                for (int h : shoes)
                    for (int k : skirts) {
                        int total = p + s + h + k;
                        if (total <= budget) ways++;
                    }
        return ways;
    }
};
