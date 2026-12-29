#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> digitsTwoFive(long long limit) {
        vector<long long> result;
        for (long long n = 1; n < limit; n++) {
            // no digit besides 2 and 5
            if (to_string(n).find_first_not_of("25") == string::npos) result.push_back(n);
        }
        return result;
    }
};
