#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maximizeSquareArea(int m, int n, vector<int>& h_fences, vector<int>& v_fences) {
        auto gaps = [](const vector<int>& lines) {
            unordered_set<int> out;
            for (int a : lines)
                for (int b : lines)
                    if (b > a) out.insert(b - a);
            return out;
        };
        vector<int> h_lines = h_fences, v_lines = v_fences;
        h_lines.push_back(1);
        h_lines.push_back(m);
        v_lines.push_back(1);
        v_lines.push_back(n);
        unordered_set<int> h_gaps = gaps(h_lines), v_gaps = gaps(v_lines);
        long long best = -1;
        for (int d : h_gaps)
            if (v_gaps.count(d)) best = max(best, (long long)d);
        if (best < 0) return -1;
        return (int)(best * best % 1000000007LL);
    }
};
