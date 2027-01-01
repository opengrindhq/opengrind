#include <vector>
using namespace std;

class Solution {
    static long long power(long long base, long long exp, long long mod) {
        long long result = 1;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }

public:
    int waysToBuildRooms(vector<int>& prevRoom) {
        const long long MOD = 1000000007LL;
        int n = prevRoom.size();
        vector<vector<int>> children(n);
        for (int room = 1; room < n; room++) children[prevRoom[room]].push_back(room);
        vector<int> order = {0};
        for (size_t k = 0; k < order.size(); k++)
            for (int child : children[order[k]]) order.push_back(child);
        vector<long long> size(n, 1);
        for (int k = n - 1; k >= 1; k--) {
            int room = order[k];
            int above = prevRoom[room];
            size[above] += size[room];
        }
        long long product = 1;
        for (int i = 0; i < n; i++) product = product * size[i] % MOD;
        long long ways = 1;
        for (int count = 2; count <= n; count++) ways = ways * count % MOD;
        return (int)(ways * power(product, MOD - 2, MOD) % MOD);
    }
};
