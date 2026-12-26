#include <string>
#include <vector>
using namespace std;

class Solution {
    bool isPrime(int n) {
        if (n < 2) return false;
        for (int d = 2; d < n; d++) {
            if (n % d == 0) return false;
        }
        return true;
    }

    bool allPrimeDigits(int n) {
        string digits = to_string(n);
        for (char c : digits) {
            if (c != '2' && c != '3' && c != '5' && c != '7') return false;
        }
        return true;
    }

public:
    vector<int> countMegaprimes(vector<vector<int>>& queries) {
        vector<int> answer;
        for (auto &q : queries) {
            int left = q[0], right = q[1];
            int count = 0;
            for (int n = left; n <= right; n++) {
                if (isPrime(n) && allPrimeDigits(n)) count++;
            }
            answer.push_back(count);
        }
        return answer;
    }
};
