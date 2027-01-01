#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    static int radical(int x) {
        int r = 1;
        for (int p = 2; p * p <= x; p++) {
            if (x % p == 0) {
                r *= p;
                while (x % p == 0) x /= p;
            }
        }
        return x > 1 ? r * x : r;
    }

    vector<long long> countPairs(vector<int>& a, vector<int>& left, vector<int>& right) {
        vector<int> rads;
        for (int x : a) rads.push_back(radical(x));
        vector<long long> answers;
        for (size_t q = 0; q < left.size(); q++) {
            unordered_map<int, int> cnt;
            long long total = 0;
            for (int i = left[q]; i <= right[q]; i++) {
                int rad = rads[i];
                int same = cnt[rad];
                total += same;
                cnt[rad] = same + 1;
            }
            answers.push_back(total);
        }
        return answers;
    }
};
