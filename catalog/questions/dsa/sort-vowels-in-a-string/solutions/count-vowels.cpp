#include <string>
using namespace std;

class Solution {
public:
    string sortVowels(string s) {
        const string order = "AEIOUaeiou";  // in code order: uppercase letters come before lowercase ones
        int counts[128] = {0};
        for (char ch : s) {
            if (order.find(ch) != string::npos) counts[(unsigned char)ch]++;
        }
        string sorted;
        for (char v : order) sorted.append(counts[(unsigned char)v], v);
        size_t next = 0;
        for (char& ch : s) {
            if (order.find(ch) != string::npos) ch = sorted[next++];
        }
        return s;
    }
};
