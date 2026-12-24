#include <algorithm>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
    vector<long long> revisions(const string& version) {
        vector<long long> numbers;
        stringstream parts(version);
        string part;
        while (getline(parts, part, '.')) {
            numbers.push_back(stoll(part));
        }
        return numbers;
    }

public:
    int compareVersion(string version1, string version2) {
        vector<long long> a = revisions(version1);
        vector<long long> b = revisions(version2);
        size_t size = max(a.size(), b.size());
        a.resize(size, 0);
        b.resize(size, 0);
        for (size_t k = 0; k < size; k++) {
            long long x = a[k], y = b[k];
            if (x != y) {
                return x < y ? -1 : 1;
            }
        }
        return 0;
    }
};
