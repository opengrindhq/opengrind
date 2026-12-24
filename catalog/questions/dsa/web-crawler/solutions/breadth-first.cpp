class Solution {
public:
    vector<string> crawl(string startUrl, HtmlParser& parser) {
        string host = hostOf(startUrl);
        unordered_set<string> seen{startUrl};
        vector<string> queue{startUrl};
        for (size_t i = 0; i < queue.size(); i++) {
            for (const string& link : parser.getUrls(queue[i])) {
                if (!seen.count(link) && hostOf(link) == host) {  // new, and on the whole host
                    seen.insert(link);
                    queue.push_back(link);
                }
            }
        }
        return queue;
    }

private:
    static string hostOf(const string& url) {
        string rest = url.substr(string("http://").size());
        return rest.substr(0, rest.find('/'));  // with no slash, all of it
    }
};
