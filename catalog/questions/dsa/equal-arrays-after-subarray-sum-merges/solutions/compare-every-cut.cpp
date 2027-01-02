#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualLength(vector<int>& a, vector<int>& b) {
        long long sum_a = 0, sum_b = 0;
        for (int x : a) sum_a += x;
        for (int y : b) sum_b += y;
        if (sum_a != sum_b) return -1;
        vector<long long> cuts_a, cuts_b;
        long long total = 0;
        for (int x : a) {
            total += x;
            cuts_a.push_back(total);
        }
        total = 0;
        for (int y : b) {
            total += y;
            cuts_b.push_back(total);
        }
        int count = 0;
        for (long long cut : cuts_b) {
            for (size_t i = 0; i < cuts_a.size(); i++) {
                if (cuts_a[i] == cut) {
                    count++;
                    break;
                }
            }
        }
        return count;
    }
};
