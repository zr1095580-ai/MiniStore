# Mini Store — QA Report
Execution status: Not run. Fill Actual Result and Status after testing; do not mark cases passed without evidence.

| ID | Feature | Scenario | Expected | Actual | Status |
|---|---|---|---|---|---|
| TC01 | Products | GET products | 200 and products returned | — | Not run |
| TC02 | Products | Create valid product | 201 Created | — | Not run |
| TC03 | Products | Create product without name | 400 Bad Request | — | Not run |
| TC04 | Products | Update test product | 200 and updated values | — | Not run |
| TC05 | Products | Delete test product | 204 No Content | — | Not run |
| TC06 | Cart | Add and remove product | Cart and total update | — | Not run |
| TC07 | Checkout | Submit valid checkout | 201 and order persisted; cart clears | — | Not run |
| TC08 | Checkout | Submit without customer name | Validation error; no order | — | Not run |

Screenshots required: GET 200, POST product 201, invalid POST 400, POST order 201. Save actual screenshots under screenshots/.
