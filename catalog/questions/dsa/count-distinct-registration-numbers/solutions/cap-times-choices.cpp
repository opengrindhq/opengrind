#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countRegistrations(int districts, int letters, vector<int>& digits) {
        long long k = digits.size();
        long long codes = min((long long)districts, k * k);
        return (int)(codes * letters * letters * k * k * k * k);
    }
};
