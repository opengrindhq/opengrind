#include <random>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(vector<int>& w) : w(w), gen(random_device{}()) {
        long long total = 0;
        for (int x : w) total += x;
        dist = uniform_int_distribution<long long>(1, total);
    }

    int pickIndex() {
        long long r = dist(gen);
        long long left = r;  // how far into the remaining weights the number still has to go
        for (int i = 0; i < (int)w.size(); i++) {
            int x = w[i];
            if (left <= x) return i;
            left -= x;
        }
        return -1;  // never reached: r is at most the total
    }

private:
    vector<int> w;
    mt19937 gen;
    uniform_int_distribution<long long> dist;
};
