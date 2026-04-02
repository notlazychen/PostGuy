# PostGuy 请求发送GUI

## 背景
在后端开发中，经常会需要手动发送HTTP、GRPC等请求单独调试一个接口。
我们通常会使用cURL命令行工具，或是PostMan、APIFox等GUI工具。
GUI工具通常都有一个问题，就是它们支持导入的curl太小了，而有时候一个接口的请求body会有10MB左右时，就会导入失败。
所以需要有一个能支持更大Body的GUI工具。

## 目标
* 能支持HTTP请求发起
* 支持curl命令导入，文件拖入导入
* 支持导入的curl的body有几十MB
* 可以选择保存请求到collection分组

## 其他要求
* 使用.net 8 sdk开发
* 用winform框架
* 代码务必简洁
* 可以跳过单元测试
* 持久化目录为data，使用json文本保存请求到文件， 请求分组的collection用文件夹区分



