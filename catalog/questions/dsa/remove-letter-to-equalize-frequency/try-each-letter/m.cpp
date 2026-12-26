#include <bits/stdc++.h>
#include <set>
#include <string>
using namespace std;

class Solution {
public:
    bool equalFrequency(string word) {
        int counts[26] = {0};
        for (char ch : word) counts[ch - 'a']++;
        for (int c = 0; c < 26; c++) {
            if (counts[c] == 0) continue;
            counts[c]--;
            set<int> present;
            for (int n : counts) {
                if (n > 0) present.insert(n);
            }
            counts[c]++;
            if (present.size() == 1) return true;
        }
        return false;
    }
};

int main(){std::string w;Solution s;while(std::cin>>w)std::cout<<s.equalFrequency(w)<<'\n';}
