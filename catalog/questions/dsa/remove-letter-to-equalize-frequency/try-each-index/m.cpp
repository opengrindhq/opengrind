#include <bits/stdc++.h>
#include <set>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    bool equalFrequency(string word) {
        for (int i = 0; i < (int)word.size(); i++) {
            string rest = word.substr(0, i) + word.substr(i + 1);
            unordered_map<char, int> counts;
            for (char ch : rest) counts[ch]++;
            set<int> different;
            for (auto& entry : counts) different.insert(entry.second);
            if (different.size() == 1) return true;
        }
        return false;
    }
};

int main(){std::string w;Solution s;while(std::cin>>w)std::cout<<s.equalFrequency(w)<<'\n';}
