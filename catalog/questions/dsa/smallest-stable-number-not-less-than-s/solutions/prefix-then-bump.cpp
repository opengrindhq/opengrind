#include <string>
using namespace std;

class Solution {
public:
    string smallestStable(string digits, int k) {
        int n = digits.size();
        string prefix = digits.substr(0, k);
        string repeated;
        for (int i = 0; i < n; i++) repeated += prefix[i % k];
        if (repeated >= digits) return repeated;
        int j = k - 1;
        while (prefix[j] == '9') { prefix[j] = '0'; j--; }
        prefix[j]++;
        repeated.clear();
        for (int i = 0; i < n; i++) repeated += prefix[i % k];
        return repeated;
    }
};
