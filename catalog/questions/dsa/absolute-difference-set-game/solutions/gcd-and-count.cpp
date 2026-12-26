#include <string>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    string setGameWinner(vector<int>& values) {
        long long g = 0, biggest = 0;
        for (int v : values) {
            g = gcdOf(g, v);
            biggest = max(biggest, (long long)v);
        }
        // The finished set is every multiple of g up to the largest value; each move adds one of them.
        long long finished = biggest / g;
        long long moves = finished - (long long)values.size();
        return moves % 2 == 1 ? "Alice" : "Bob";
    }

private:
    static long long gcdOf(long long a, long long b) {
        while (b != 0) {
            long long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
};
