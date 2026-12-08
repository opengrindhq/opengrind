class Solution {
public:
    vector<string> crawl(string startUrl, HtmlParser& parser) {
        set<string> seen{startUrl};
        vector<string> queue{startUrl};
        for (size_t i = 0; i < queue.size(); i++) {
            for (const string& link : parser.getUrls(queue[i])) {
                if (seen.insert(link).second) queue.push_back(link);
            }
        }
        return vector<string>(seen.begin(), seen.end());
    }
};
