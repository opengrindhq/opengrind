#include <vector>
using namespace std;

class Solution {
public:
    bool isPrime(int x) {
        if (x < 2) return false;
        for (long long i = 2; i * i <= x; i++) {
            if (x % i == 0) return false;
        }
        return true;
    }

    vector<int> closestPrimes(int n) {
        if (isPrime(n)) return {n};
        int low = n - 1;
        while (low >= 2 && !isPrime(low)) low--;
        int high = n + 1;
        while (!isPrime(high)) high++;
        if (low < 2) return {high};
        int down = n - low, up = high - n;
        if (down < up) return {low};
        if (up < down) return {high};
        return {low, high};
    }
};
